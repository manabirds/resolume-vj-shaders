/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "voxelColor", "TYPE": "color", "DEFAULT": [0.2, 1.0, 0.6, 1.0] } ] }*/
void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec2 st = p * gridScale;
    st.y += sin(st.x + t) * waveHeight;
    vec2 ip = floor(st);
    vec2 fp = fract(st) - 0.5;
    
    float wave = sin(ip.x * 0.5 + ip.y * 0.5 + t);
    float box = max(abs(fp.x), abs(fp.y));
    float edge = smoothstep(0.45, 0.4, box);
    
    vec3 col = voxelColor.rgb * edge * (0.5 + 0.5 * wave);
    col += vec3(0.0, 0.4, 0.8) * (1.0 - box) * 0.3;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
