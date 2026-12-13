/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 }, { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }, { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.8, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    vec3 ro = vec3(0.0, 6.0, -8.0 + sin(t) * 1.5);
    vec3 ta = vec3(0.0, 0.0, 0.0);
    
    vec3 ww = normalize(ta - ro);
    vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
    vec3 vv = normalize(cross(uu, ww));
    
    vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.5 * ww);
    
    vec3 col = vec3(0.02, 0.02, 0.04);
    
    float tMax = 25.0;
    float d = 0.0;
    float th = 0.0;
    
    for(int i = 0; i < 40; i++) {
        vec3 p = ro + rd * d;
        
        vec2 gv = p.xz;
        float scale = gridScale;
        vec2 id = floor(gv * scale) / scale;
        
        float distFromCenter = length(id);
        float h = sin(id.x * 2.0 + t) * cos(id.y * 2.0 + t) * waveHeight;
        h += audioBass * 0.8 * exp(-distFromCenter * 0.5);
        h += beat * 0.4;
        
        vec3 bp = vec3(fract(gv.x * scale) - 0.5, p.y - h * 0.5, fract(gv.y * scale) - 0.5);
        float boxDist = sdBox(bp, vec3(0.42, abs(h) * 0.5 + 0.1, 0.42)) / scale;
        
        th = boxDist;
        d += th * 0.8;
        if(th < 0.002 || d > tMax) break;
    }
    
    if(d < tMax) {
        vec3 p = ro + rd * d;
        vec2 gv = p.xz * gridScale;
        vec2 fp = fract(gv) - 0.5;
        
        float edge = max(abs(fp.x), abs(fp.y));
        float glow = smoothstep(0.35, 0.48, edge);
        
        vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, 0.5 + 0.5 * sin(p.x + p.z + t));
        
        if (hueShift > 0.001) {
            vec3 hsv = vec3(fract(hueShift + length(p.xz) * 0.05), 0.8, 1.0);
            baseCol = hsv2rgb(hsv);
        }
        
        col = baseCol * (0.3 + 0.7 * abs(rd.y)) + glow * baseCol * 1.5;
        col += vec3(audioMed * 0.3);
    }
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
