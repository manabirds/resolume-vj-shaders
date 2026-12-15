/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 }, { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "elevation", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float ct = cos(t);
    float st = sin(t);
    
    vec2 p = uv * gridScale;
    p.y += elevation * 2.0;
    
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    
    float wave = sin(id.x * 0.5 + ct * 3.0) * cos(id.y * 0.5 + st * 3.0) * waveHeight;
    wave += audioMed * 0.5;
    
    float box = max(abs(f.x), abs(f.y));
    float cubeFace = smoothstep(0.45, 0.48, box);
    
    vec3 col = vec3(0.0);
    if (box < 0.48) {
        vec3 baseTint = hsv2rgb(vec3(hueShift + (id.x + id.y) * 0.02, 0.8, 0.9)) * primaryColor.rgb;
        float shading = (f.x + f.y + 1.0) * 0.5;
        col = baseTint * (shading + 0.3 + wave * 0.2);
        
        float edge = step(0.4, box);
        col += vec3(1.0) * edge * edgeGlow;
    }
    
    col += vec3(0.02, 0.05, 0.1) * (1.0 - length(uv) * 0.5);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
