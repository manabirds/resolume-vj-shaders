/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "depthScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.8, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.6;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float z = mod(1.0 / (r + 0.1) + t * 2.0, 10.0);
    
    float angStep = 6.2831853 / complexity;
    float an = mod(a, angStep) - angStep * 0.5;
    vec2 pGeo = vec2(sin(an), cos(an)) * r;
    
    float mandala = abs(sin(pGeo.x * 10.0 + t) * cos(pGeo.y * 10.0 - t));
    mandala = smoothstep(0.1, 0.2, mandala);
    
    float tunnel = abs(sin(z * 3.14159 + audioMed * 2.0));
    tunnel = pow(tunnel, 3.0);
    
    float pattern = mandala * tunnel;
    
    float hue = mod(hueShift + z * 0.1 + r * 0.2 + sin(t) * 0.1, 1.0);
    vec3 baseCol = hsv2rgb(vec3(hue, 0.8, 1.0)) * primaryColor.rgb;
    
    vec3 col = baseCol * pattern * (glowIntensity + beatPulse);
    col += vec3(0.05 / (r + 0.1)) * primaryColor.rgb;
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
