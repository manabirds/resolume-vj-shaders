/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.6, 1.0, 1.0] } ] }*/
vec3 hash33(vec3 p) {
    p = fract(p * vec3(443.897, 441.423, 437.195));
    p += dot(p, p.yxz + 19.19);
    return fract(vec3((p.x + p.y) * p.z, (p.x + p.z) * p.y, (p.y + p.z) * p.x));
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
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * scale;
    p += tCircle * 0.2;
    
    vec3 accum = vec3(0.0);
    float minDist = 100.0;
    vec3 cellId = vec3(0.0);
    
    vec2 g = floor(p);
    vec2 f = fract(p);
    
    for(int y=-1; y<=1; y++) {
        for(int x=-1; x<=1; x++) {
            vec2 b = vec2(float(x), float(y));
            vec3 h = hash33(vec3(g + b, 1.0));
            vec2 r = b + h.xy * 0.8 - f;
            float d = dot(r, r);
            if(d < minDist) {
                minDist = d;
                cellId = h;
            }
        }
    }
    
    float facet = sqrt(minDist);
    float edge = smoothstep(0.0, 0.08, facet);
    
    float caustics = pow(1.0 - facet, 3.0) * (0.5 + 0.5 * sin(TIME * speed * 2.0 + cellId.x * 10.0));
    
    vec3 baseCol = gemColor.rgb;
    float hShift = mod(rgb2hsv(baseCol).x + hueShift + cellId.x * 0.2, 1.0);
    vec3 shiftedCol = hsv2rgb(vec3(hShift, 0.8, 1.0));
    
    vec3 colR = shiftedCol * pow(clamp(1.0 - facet + dispersion, 0.0, 1.0), 2.0);
    vec3 colG = shiftedCol * pow(clamp(1.0 - facet, 0.0, 1.0), 2.0);
    vec3 colB = shiftedCol * pow(clamp(1.0 - facet - dispersion, 0.0, 1.0), 2.0);
    
    accum = vec3(colR.r, colG.g, colB.b) * caustics * glowIntensity;
    accum += vec3(1.0) * (1.0 - edge) * 0.8 * glowIntensity;
    
    float audioBoost = 1.0 + audioBass * 0.5;
    accum *= audioBoost;
    
    float alpha = clamp(max(accum.r, max(accum.g, accum.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(accum, alpha);
}
