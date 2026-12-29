/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Layer 3 Overlay / Blend: Add or Screen - Sacred geometry kaleidoscopic mandala and tunnel.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv) * uScale;
    float a = atan(uv.y, uv.x) + t;
    
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float segments = 6.0;
    a = mod(a, 6.28318 / segments) - 3.14159 / segments;
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    float pattern = abs(sin(p.x * 10.0 + t) * cos(p.y * 10.0 - t));
    
    float ring = abs(sin(r * 12.0 - t * 2.0));
    float line = smoothstep(0.1, 0.0, ring) + smoothstep(0.1, 0.0, pattern);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * line * (1.0 + audioBoost * 2.0);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
