/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] EDM Festival high-speed 3D perspective neon tunnel overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = uv * 2.0;
    float r = length(p);
    float angle = atan(p.y, p.x);
    
    float audioDrive = 1.0 + 2.0 * shapeAudio(uAudioLow);
    float z = fract(1.0 / (r + 0.01) - t * 0.5);
    
    float gate = abs(max(abs(p.x), abs(p.y)) - (0.2 + 0.1 * sin(t + z * 6.28)));
    float line = smoothstep(0.05, 0.0, gate);
    
    vec3 col = vec3(0.0);
    vec3 neonCyan = vec3(0.0, 0.9, 1.0);
    vec3 neonMagenta = vec3(1.0, 0.1, 0.8);
    
    col += mix(neonCyan, neonMagenta, sin(z * 6.28 + t) * 0.5 + 0.5) * line * uGlow * audioDrive / (r + 0.2);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
