/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Atmospheric background visual for Layer 2 with clean organic motion and alpha = 1.0.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.8, "MAX": 5.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 p = uv * uScale;
    p.x += sin(p.y * uDensity + t) * 0.5;
    p.y += cos(p.x * uDensity - t) * 0.5;
    
    float n = sin(p.x + p.y + t) * 0.5 + 0.5;
    
    vec3 col = vec3(0.02, 0.05, 0.12);
    vec3 plasma = mix(vec3(0.0, 0.2, 0.4), vec3(0.1, 0.05, 0.3), n);
    col += plasma * 0.6;
    
    gl_FragColor = vec4(col, 1.0);
}
