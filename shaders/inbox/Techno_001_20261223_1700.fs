/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Layer 3 Overlay / Blend: Add or Screen - Heavy architectural Techno & Industrial brutalist panels.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453123); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = uv * uScale;
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float block = step(0.4, abs(f.x)) + step(0.4, abs(f.y));
    
    float h = hash(id);
    float gate = step(0.5, sin(t + h * 6.28318));
    
    vec3 col = vec3(0.1, 0.12, 0.15) * block;
    col += vec3(1.0, 0.1, 0.2) * (1.0 - block) * gate * (1.0 + audioBoost * 2.0);
    col += vec3(0.0, 0.9, 1.0) * smoothstep(0.45, 0.48, max(abs(f.x), abs(f.y)));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
