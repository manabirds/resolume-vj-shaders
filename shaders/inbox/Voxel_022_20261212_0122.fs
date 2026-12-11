/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 10.0, "MIN": 5.0, "MAX": 25.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.14 } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float cT = cos(t);
    float sT = sin(t);
    
    vec2 gridUV = uv * density;
    vec2 id = floor(gridUV);
    vec2 f = fract(gridUV) - 0.5;
    
    float wave = sin(id.x * 0.5 + cT * 2.0) * cos(id.y * 0.5 + sT * 2.0);
    float height = wave * 0.5 + 0.5;
    
    float dist = length(f);
    float cube = smoothStep(0.4, 0.35, max(abs(f.x), abs(f.y)) - height * 0.1);
    
    vec3 baseCol = hsv2rgb(vec3(fract(hueShift + id.x * 0.05 + id.y * 0.05), 0.8, 0.9));
    vec3 col = baseCol * cube * (0.5 + height * 0.5) * glowIntensity;
    
    float edge = smoothStep(0.38, 0.35, max(abs(f.x), abs(f.y)));
    col += vec3(0.0, 0.8, 1.0) * (1.0 - edge) * cube * 0.7;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
