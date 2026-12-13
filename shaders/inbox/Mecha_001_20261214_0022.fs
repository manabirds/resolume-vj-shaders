/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "coreSize", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "gearCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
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
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float gearA = a * gearCount + t * 2.0;
    float gear = smoothstep(0.4, 0.45, sin(gearA) * 0.15 + 0.5);
    float ring1 = abs(r - 0.5) < 0.03 ? 1.0 : 0.0;
    float ring2 = abs(r - coreSize) < 0.02 ? 1.0 : 0.0;
    
    float plasmaAngle = a - t * 4.0;
    float plasma = sin(plasmaAngle * 6.0 + sin(r * 10.0 - t * 2.0) * 3.0);
    plasma = smoothstep(0.2, 0.9, plasma * 0.5 + 0.5);
    
    float reticle = abs(r - (0.7 + tCircle.x * 0.05)) < 0.015 && (mod(a + t, 1.57) < 0.8) ? 1.0 : 0.0;
    
    vec3 baseCol = coreColor.rgb;
    float hShift = mod(rgb2hsv(baseCol).x + hueShift, 1.0);
    vec3 activeCol = hsv2rgb(vec3(hShift, 0.9, 1.0));
    
    vec3 accum = vec3(0.0);
    accum += activeCol * plasma * (1.0 - smoothstep(0.0, coreSize, r)) * 2.0;
    accum += activeCol * ring2 * 2.5;
    accum += vec3(0.8, 0.9, 1.0) * gear * smoothstep(coreSize, 0.6, r) * (1.0 - smoothstep(0.6, 0.65, r));
    accum += activeCol * ring1 * 1.5;
    accum += vec3(1.0, 0.2, 0.4) * reticle * 2.0;
    
    float centerGlow = smoothstep(0.4, 0.0, r);
    accum += activeCol * centerGlow * (0.5 + 0.5 * sin(TIME * speed * 4.0));
    
    accum *= glowIntensity * (1.0 + audioMed * 0.6);
    
    float alpha = clamp(max(accum.r, max(accum.g, accum.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(accum, alpha);
}
