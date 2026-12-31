/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp topographic elevation contour lines flow across an isometric simulated mountainous relief map.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    uv.y += uTilt;
    vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.2;
    
    float h = sin(p.x * 2.0 + cos(p.y * 2.0)) * 0.5 + 0.5;
    h += cos(p.y * 3.0 - sin(p.x * 1.5)) * 0.25;
    
    float contour = abs(fract(h * uLevels + audioMid * 0.5) - 0.5) / max(fwidth(h * uLevels), 0.0001);
    float line = smoothstep(0.15, 0.0, contour);
    
    vec3 col = mix(vec3(0.0, 0.6, 0.9), vec3(1.0, 0.8, 0.2), h) * line;
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
