/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A rotating green radar sweep beam illuminates concentric range rings and fading target blips.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float TWO_PI = 6.2831853;

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft) { return pow(clamp(rawFft, 0.0, 1.0), 2.5); }

float hash(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float high = shapedFft(uAudioHigh);
    
    // Concentric Rings
    float rings = abs(sin(r * uRings * TWO_PI));
    float ringMask = smoothstep(0.05, 0.0, rings - 0.9);
    
    // Radar Sweep
    float sweepAngle = mod(theta - t, TWO_PI);
    float sweep = exp(-uSweepFade * sweepAngle);
    
    // Blips
    float blips = 0.0;
    for (int i = 0; i < 8; i++) {
        if (float(i) >= uBlipCount) continue;
        float seed = float(i) * 1.618;
        float blipAngle = hash(seed) * TWO_PI;
        float blipRadius = 0.2 + 0.6 * hash(seed + 1.0);
        vec2 blipPos = vec2(blipRadius * cos(blipAngle), blipRadius * sin(blipAngle));
        float d = length(uv - blipPos);
        float flash = step(abs(mod(theta - t, TWO_PI)), 0.1) * (1.0 + high * 2.0);
        blips += smoothstep(0.03, 0.0, d) * flash;
    }
    
    vec3 col = vec3(0.0);
    vec3 radarGreen = vec3(0.1, 1.0, 0.4);
    vec3 blipWhite = vec3(1.0, 1.0, 1.0);
    
    col += radarGreen * ringMask * 0.4;
    col += radarGreen * sweep * uGlow;
    col += blipWhite * blips * uGlow;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
