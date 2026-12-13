/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] } ] }*/
float random(vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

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
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float sliceY = floor(uv.y * density * 2.0) / (density * 2.0);
    float sliceOffset = (random(vec2(sliceY, floor(t * 2.0))) - 0.5) * glitchAmount;
    if (abs(sin(t * 4.0 + sliceY * 10.0)) > 0.8) {
        uv.x += sliceOffset;
    }
    
    vec2 st = uv * vec2(density, density * 2.0);
    vec2 ipos = floor(st);
    vec2 fpos = fract(st);
    
    float r_num = random(ipos + vec2(floor(t * 3.0)));
    float stream = step(0.7, r_num) * smoothstep(0.0, 1.0, fract(fpos.y - t * 4.0));
    
    float gridLine = smoothstep(0.9, 1.0, fpos.x) + smoothstep(0.9, 1.0, fpos.y);
    
    vec3 baseCol = neonColor.rgb;
    float hShift = mod(rgb2hsv(baseCol).x + hueShift + uv.y * 0.2, 1.0);
    vec3 colMain = hsv2rgb(vec3(hShift, 0.9, 1.0));
    
    float rShift = glitchAmount * tCircle.x;
    float bShift = -glitchAmount * tCircle.x;
    
    float colR = step(0.6, random(ipos + vec2(1.0))) * smoothstep(0.0, 1.0, fract(fpos.y - t * 4.0 + rShift));
    float colB = step(0.6, random(ipos + vec2(2.0))) * smoothstep(0.0, 1.0, fract(fpos.y - t * 4.0 + bShift));
    
    vec3 accum = vec3(0.0);
    accum.r += colR * colMain.r * 2.0;
    accum.g += stream * colMain.g * 2.5;
    accum.b += colB * colMain.b * 2.0;
    
    accum += colMain * gridLine * 0.2;
    
    float scanline = sin(uv.y * RENDERSIZE.y * 1.5) * 0.15 + 0.85;
    accum *= scanline;
    
    accum *= glowIntensity * (1.0 + audioHigh * 0.7);
    
    gl_FragColor = vec4(accum, 1.0);
}
