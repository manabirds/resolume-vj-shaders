/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Razor-sharp elevation contour rings flow organically like shifting terrain maps over a pitch-black abyss.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(audioMed + uAudioMid, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale + vec2(cos(t * 0.5), sin(t * 0.5)) * 0.2;
    float h = 0.5 + 0.5 * sin(p.x * 2.0 - t) * cos(p.y * 2.0 + t);
    h += 0.25 * sin(p.x * 4.0 + p.y * 4.0);
    
    float levels = uLevels + audio * 4.0;
    float contour = abs(fract(h * levels) - 0.5) / max(fwidth(h * levels), 0.0001);
    float line = exp(-contour * 1.5);
    
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.85, 0.2), h) * line;
    col = col / (1.0 + col);
    
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
