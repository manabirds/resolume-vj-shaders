/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A single unbroken glowing Hilbert fractal labyrinth spans pitch-black space as luminous comet packets race continuously along its intricate space-filling bends.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 3.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0);
    float bass = shapeAudio(uAudioLow);
    
    vec2 p = uv + 0.5;
    float d = 1.0;
    float pathIndex = 0.0;
    
    // Simplified recursive folding approximation for Hilbert curve distance
    vec2 q = p;
    for(int i = 0; i < 4; i++) {
        if (float(i) >= uOrder) break;
        q = fract(q * 2.0);
        d = min(d, min(abs(q.x - 0.5), abs(q.y - 0.5)));
        pathIndex += q.x + q.y;
    }
    
    float line = smoothstep(uLineWidth, 0.0, d);
    float pulse = sin(pathIndex * uPulseCount - t * 3.14159) * 0.5 + 0.5;
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.8, 1.0) * line * uGlow;
    col += vec3(0.8, 0.9, 1.0) * line * pulse * (1.0 + bass * 2.0);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
