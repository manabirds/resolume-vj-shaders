/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 }, { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = phase * 6.2831853;
    
    vec2 p = uv * gridScale;
    p.y += t * 0.5;
    
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    
    float wave = sin(ip.x * 0.5 + t) * cos(ip.y * 0.5 + t) * waveHeight;
    wave += audioBass * 1.5;
    
    float dist = length(fp);
    float box = max(abs(fp.x), abs(fp.y));
    float edge = smoothstep(0.45, 0.48, box);
    
    vec3 col = vec3(0.0);
    float topShade = clamp(wave / waveHeight * 0.5 + 0.5, 0.2, 1.0);
    
    vec3 cubeCol = hsv2rgb(vec3(hueShift + ip.x * 0.02 + ip.y * 0.02, 0.8, topShade));
    col += cubeCol * (1.0 - edge);
    
    vec3 neon = mix(neonColor.rgb, hsv2rgb(vec3(hueShift + 0.5, 0.9, 1.0)), 0.5);
    col += neon * edge * (1.0 + audioHigh * 2.0);
    
    col *= glowIntensity;
    
    gl_FragColor = vec4(col, 1.0);
}
