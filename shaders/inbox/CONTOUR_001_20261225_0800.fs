/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp topographic elevation contour lines.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.y += uv.y * uTilt;
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec2 p = uv + tCircle * 0.2;
    float h = sin(p.x) * cos(p.y) + sin(p.x * 0.5 + p.y * 0.5) * 0.5;
    
    float f = h * uLevels;
    float line = abs(fract(f) - 0.5) / max(fwidth(f), 1e-4);
    float contour = 1.0 - smoothstep(0.0, 1.5, line);
    
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.8, 0.2), h * 0.5 + 0.5);
    col *= contour * (1.0 + audioMod * 2.0);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= 1.0 - smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
