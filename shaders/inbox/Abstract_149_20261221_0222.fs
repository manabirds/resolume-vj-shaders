/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "swirlDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.5, "MAX": 1.5 }, { "NAME": "colorTint", "TYPE": "color", "DEFAULT": [0.8, 0.1, 0.9, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    float cTime = cos(t);
    float sTime = sin(t);
    
    vec2 pCoord = uv * swirlDensity;
    for(int i = 1; i < 4; i++) {
        float fi = float(i);
        pCoord.x += sin(pCoord.y + cTime * fi + float(i)) / fi;
        pCoord.y += cos(pCoord.x - sTime * fi + float(i)) / fi;
    }
    
    float val = sin(pCoord.x + pCoord.y + t);
    val = abs(val);
    val = pow(val, 1.5);
    
    float audioVal = audioMed * 0.4;
    float hue = fract(hueShift + length(uv) * 0.3 + t * 0.05 + audioVal);
    vec3 baseCol = hsv2rgb(vec3(hue, 0.8, 1.0));
    
    vec3 col = baseCol * val * (1.5 + audioBass);
    col = mix(col, colorTint.rgb, 0.3 * val);
    col *= glowIntensity;
    
    gl_FragColor = vec4(col, 1.0);
}
