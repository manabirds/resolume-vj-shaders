/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scaleVal", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }, { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] } ] }*/

vec3 rgb2hsv(vec3 c) {
    vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
    vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;
    return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scaleVal;
    
    float t = TIME * speed * 0.5 + phase * 2.0;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float tunnelZ = 0.5 / (r + 0.05) + t * 2.0;
    float id = floor(tunnelZ);
    float f = fract(tunnelZ);
    
    float sides = density;
    float sector = mod(a * sides / 3.14159 + t, 1.0);
    
    vec2 p = vec2(r * cos(a * sides), r * sin(a * sides));
    float grid = abs(fract(tunnelZ * 2.0) - 0.5);
    float gate = smoothstep(0.4, 0.45, abs(fract(a * sides / 6.2831853 + tunnelZ * 0.1) - 0.5));
    
    float lineDist = abs(fract(tunnelZ) - 0.5);
    float beam = smoothstep(0.45, 0.5, lineDist);
    
    vec3 col1 = primaryColor.rgb;
    vec3 col2 = secondaryColor.rgb;
    
    vec3 col = mix(col1, col2, sin(id * 0.5 + t) * 0.5 + 0.5);
    col *= (1.0 - r) * beam * (1.0 + beat * 2.0);
    col *= glow;
    
    float centerGlow = 0.1 / (r + 0.02);
    col += col1 * centerGlow * (0.5 + 0.5 * audioMed);
    
    vec3 hsv = rgb2hsv(col);
    hsv.x = mod(hsv.x + hueShift, 1.0);
    col = hsv2rgb(hsv);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}