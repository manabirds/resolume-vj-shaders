/*{
"ISFVSN": "2.0",
"CATEGORIES": ["RADAR"],
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] A razor rotating azimuth cursor sweeps crisp hairline range reticles and outer bearing ticks, reviving echoing contact pips whose phosphor decay wedges taper cleanly into pitch darkness.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5},
{"NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0},
{"NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0},
{"NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0},
{"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
]
}*/
#ifdef GL_ES
precision mediump float;
#endif

#define TWO_PI 6.2831853

float hash(float n) {
    return fract(sin(n) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    if (theta < 0.0) theta += TWO_PI;
    
    float t = TIME * uSpeed;
    float rot = mod(t, TWO_PI);
    
    float ring = abs(fract(r * uRings) - 0.5);
    float ringLine = smoothstep(0.05, 0.0, ring);
    
    float angleDiff = mod(rot - theta, TWO_PI);
    float sweep = exp(-uSweepFade * angleDiff);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * (ringLine * 0.5 + sweep);
    
    for (int i = 0; i < 8; i++) {
        if (float(i) >= uBlipCount) break;
        float blipAng = hash(float(i) * 12.3) * TWO_PI;
        float blipRad = 0.2 + 0.6 * hash(float(i) * 45.1);
        vec2 blipPos = vec2(cos(blipAng), sin(blipAng)) * blipRad;
        
        float d = length(uv - blipPos);
        float blip = smoothstep(0.03, 0.0, d) * step(abs(mod(rot - blipAng, TWO_PI)), 0.2);
        blip *= (1.0 + 2.0 * pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));
        col += vec3(1.0, 1.0, 1.0) * blip;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
