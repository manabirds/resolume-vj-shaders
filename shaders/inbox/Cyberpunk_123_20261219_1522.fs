/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] }, { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    
    vec2 p = uv / max(abs(uv.y), 0.05);
    float z = fract(p.y * 2.0 - t);
    
    float gate = abs(p.x) - (1.0 - z);
    float line = smoothstep(0.05, 0.0, abs(gate));
    
    vec3 col = vec3(0.0);
    vec3 col1 = primaryColor.rgb;
    vec3 col2 = secondaryColor.rgb;
    
    col += mix(col1, col2, z) * line * (1.0 / z) * glowIntensity;
    
    float floorGrid = step(0.9, fract(p.x * 5.0)) + step(0.9, fract(z * 10.0));
    col += col1 * floorGrid * smoothstep(0.0, -0.2, uv.y) * 0.5;
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
