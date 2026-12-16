/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gearScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float gear(vec2 p, float r, float teeth, float width) {
    float d = length(p) - r;
    float a = atan(p.y, p.x);
    float t = cos(a * teeth);
    return d - t * width;
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float audioBoost = 1.0 + audioBass * 0.5;
    
    vec2 p1 = uv * rot(t * 0.5);
    vec2 p2 = uv * rot(-t * 0.7);
    
    float g1 = gear(p1 * gearScale, 0.35, 12.0, 0.03);
    float g2 = gear(p2 * gearScale, 0.22, 8.0, 0.04);
    
    float coreDist = length(uv);
    float ring = abs(coreDist - 0.15) - 0.015;
    float plasma = sin(atan(uv.y, uv.x) * 16.0 + t * 4.0) * 0.02;
    float core = ring + plasma;
    
    float crosshair = min(abs(sdBox(uv * rot(t), vec2(0.45, 0.005))), abs(sdBox(uv * rot(-t), vec2(0.005, 0.45))));
    
    float mask1 = smoothstep(0.008, 0.0, abs(g1));
    float mask2 = smoothstep(0.008, 0.0, abs(g2));
    float maskCore = smoothstep(0.005, 0.0, core) * audioBoost;
    float maskCross = smoothstep(0.004, 0.0, crosshair);
    
    vec3 colBase = primaryColor.rgb;
    vec3 col1 = colBase * mask1 * 1.2;
    vec3 col2 = (colBase.gbr + vec3(0.2, -0.1, 0.3)) * mask2 * 1.5;
    vec3 colC = vec3(1.0, 0.4, 0.1) * maskCore * 2.0;
    vec3 colX = vec3(0.0, 1.0, 0.8) * maskCross * 0.8;
    
    vec3 finalCol = (col1 + col2 + colC + colX) * glowIntensity;
    
    float baseHue = atan(colBase.g, colBase.r) + hueShift * 6.2831853;
    finalCol = mix(finalCol, finalCol.grb * hsv2rgb(vec3(baseHue, 0.8, 1.0)), hueShift);
    
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalCol, alpha);
}
