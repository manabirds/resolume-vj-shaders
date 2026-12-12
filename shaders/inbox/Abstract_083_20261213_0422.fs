/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "plasmaDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.8, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioHigh * 0.8;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    a += sin(r * vortexTwist - t) * 1.5 + cos(t * 0.5);
    vec2 warpUV = vec2(cos(a), sin(a)) * r;
    
    float p1 = sin(warpUV.x * plasmaDensity + t) + cos(warpUV.y * plasmaDensity - t);
    float p2 = sin(warpUV.x * (plasmaDensity * 2.0) - t * 1.5) * cos(warpUV.y * (plasmaDensity * 2.0) + t * 1.5);
    float plasma = abs(p1 + p2) * 0.5;
    
    plasma = pow(plasma, 1.5);
    
    float hue = mod(hueShift + r * 0.5 + sin(t * 0.5) * 0.2 + plasma * 0.3, 1.0);
    vec3 colorMix = hsv2rgb(vec3(hue, 0.9, 1.0)) * primaryColor.rgb;
    
    vec3 col = colorMix * plasma * (glowIntensity + beatPulse);
    col += vec3(0.1 / (r + 0.2)) * primaryColor.rgb * (0.5 + audioBass);
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
