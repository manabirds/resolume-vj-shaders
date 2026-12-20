/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }, { "NAME": "rotationAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": -3.14, "MAX": 3.14 } ] }*/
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
    float tLoop = mod(TIME * speed, 8.0) / 8.0;
    float t = tLoop * 6.2831853;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x) + rotationAngle + sin(t) * 0.2;
    
    float fold = 6.0;
    a = mod(a, 6.2831853 / fold) - (3.14159 / fold);
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    float z = 0.5 / (r + 0.1) + t;
    float pat = sin(p.x * scale + z) * cos(p.y * scale - z);
    
    float audioBoost = 1.0 + audioBass * 0.8 + audioVolume * 0.5;
    float intensity = smoothstep(0.2, 0.9, abs(pat)) * glow * audioBoost;
    intensity *= smoothstep(1.2, 0.2, r);
    
    vec3 baseCol = primaryColor.rgb;
    vec3 hsv = rgb2hsv(baseCol);
    hsv.x = fract(hsv.x + hueShift + tLoop);
    vec3 col = hsv2rgb(hsv) * intensity;
    
    col = col / (col + vec3(1.0));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
