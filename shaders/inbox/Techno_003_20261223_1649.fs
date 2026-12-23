/*{ "ISFVSN": "2.0", "DESCRIPTION": "Heavy architectural Techno and Industrial VJ visual with 2.5D SDF lighting.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec2 grid = abs(fract(uv * uScale + vec2(0.0, t * 0.2)) - 0.5);
    float line = max(grid.x, grid.y);
    float structure = 1.0 - smoothstep(0.01, 0.05, line);
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 metal = vec3(0.15, 0.18, 0.22);
    vec3 neon = vec3(1.0, 0.1, 0.3) * (1.0 + audioKick * 3.0);
    
    vec3 col = mix(metal, neon, structure * uGlow);
    col += vec3(0.0, 0.8, 1.0) * (1.0 - length(uv)) * 0.3;
    
    gl_FragColor = vec4(col, 1.0);
}
