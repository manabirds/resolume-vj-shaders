/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A harmonic array of glowing spherical orbs swings freely from fixed top anchors, tracing intricate phase-shifted Lissajous trails across a pitch-black stage.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float mid = shapeAudio(uAudioMid);
    
    vec3 col = vec3(0.0);
    int count = int(clamp(uOrbCount, 6.0, 20.0));
    
    for (int i = 0; i < 20; i++) {
        if (float(i) >= float(count)) break;
        float fi = float(i);
        float freq = 1.0 + fi * uDetune;
        float angle = sin(t * freq) * 0.8;
        
        vec2 pivot = vec2(mix(-0.6, 0.6, fi / 19.0), 0.8);
        vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * 0.7;
        
        float d = length(uv - orbPos);
        float orbGlow = smoothstep(uOrbSize + 0.015, uOrbSize, d) * (1.0 + mid * 1.5);
        
        vec3 orbCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.1, 0.9), fi / 19.0);
        col += orbCol * orbGlow;
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
