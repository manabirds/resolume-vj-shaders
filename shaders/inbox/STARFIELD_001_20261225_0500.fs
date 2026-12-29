/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial comet trails flying outward with central safe zone.", "CREDIT": "Expert VJ", "CATEGORIES": ["STARFIELD"], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    float audioMod = shapeAudio(uAudioLow);
    
    if (r > uSpread) {
        for (int i = 0; i < 4; i++) {
            float id = float(i) + 1.0;
            float seed = hash(id * 12.9898 + uDensity);
            float speedMult = 1.0 + seed * 2.0;
            float pos = fract(loopProgress * speedMult + seed);
            float rayDist = abs(fract(theta / 6.2831853 * (10.0 * uDensity) + seed) - 0.5);
            
            float trail = smoothstep(uTrailLength, 0.0, abs(r - pos * 1.2));
            trail *= smoothstep(0.1, 0.0, rayDist);
            
            vec3 tint = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), seed);
            col += tint * trail * (0.5 + audioMod);
        }
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
