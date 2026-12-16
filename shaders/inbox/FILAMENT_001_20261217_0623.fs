/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    a = mod(a, 6.2831853 / uSymmetry);
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    float n = sin(p.x * 4.0 + t) * cos(p.y * 4.0 - t);
    float arc = 1.0 - abs(n);
    arc = pow(arc, uTightness + uAudioHigh * 5.0);
    
    vec3 col = vec3(0.4, 0.8, 1.0) * arc * 2.0;
    col += vec3(0.8, 0.2, 1.0) * arc * arc;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
