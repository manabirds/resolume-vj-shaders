/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["RADAR"],
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A glowing green phosphor sweep beam rotates across concentric distance rings, leaving fading target blips.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    if (theta < 0.0) theta += TWO_PI;
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float sweepAngle = mod(theta - t, TWO_PI);
    
    vec3 col = vec3(0.0);
    
    // Concentric rings
    float ringVal = fract(r * uRings);
    float ringLine = smoothstep(0.02, 0.0, abs(ringVal - 0.5) - 0.45);
    col += vec3(0.0, 0.6, 0.8) * ringLine * 0.5;
    
    // Crosshairs
    float cross = smoothstep(0.003, 0.0, abs(uv.x)) + smoothstep(0.003, 0.0, abs(uv.y));
    col += vec3(0.0, 0.8, 0.5) * cross * 0.3;
    
    // Sweep beam afterglow
    float sweep = exp(-uSweepFade * sweepAngle);
    col += vec3(0.1, 1.0, 0.6) * sweep;
    
    // Blips
    float audioBoost = shapeAudio(uAudioHigh);
    for(int i = 0; i < 8; i++) {
        if(float(i) < uBlipCount) {
            float h = fract(sin(float(i) * 127.1) * 43758.5453);
            float blipR = 0.15 + 0.6 * h;
            float blipTheta = fract(h * 17.0) * TWO_PI;
            vec2 blipPos = vec2(blipR * cos(blipTheta), blipR * sin(blipTheta));
            float d = length(uv - blipPos);
            float distToSweep = abs(mod(theta - blipTheta + t, TWO_PI) - t);
            float flash = step(distToSweep, 0.3) * (1.0 + 3.0 * audioBoost);
            float blipDot = smoothstep(0.03, 0.005, d) * flash;
            col += vec3(1.0, 1.0, 1.0) * blipDot;
        }
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if(uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
