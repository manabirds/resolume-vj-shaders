/*{ "ISFVSN": "2.0", "TYPE": "RENDERER", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 25.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 p = uv * uScale;
    p.y += t;
    
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    
    float wave = sin(id.x * 0.5 + t) * cos(id.y * 0.5 + t) * uHeight;
    
    float d = length(f);
    float cube = smoothstep(0.45, 0.4, max(abs(f.x), abs(f.y)));
    
    vec3 baseCol = hsv2rgb(vec3(fract(id.x * 0.05 + id.y * 0.05 + hueShift), 0.8, 0.9));
    
    float shade = 0.5 + 0.5 * wave;
    vec3 col = baseCol * cube * shade;
    
    float edge = smoothstep(0.38, 0.42, max(abs(f.x), abs(f.y))) * (1.0 - cube);
    col += baseCol * edge * 2.0;
    
    gl_FragColor = vec4(col, 1.0);
}
