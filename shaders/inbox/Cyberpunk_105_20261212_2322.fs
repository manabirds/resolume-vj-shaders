/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "laserPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed * 0.5, 8.0) / 8.0;
    float zOffset = loopProgress * 4.0;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    vec2 p = uv / (abs(uv.x) + abs(uv.y) + 0.01);
    float r = length(uv);
    
    float z = fract(1.0 / (r + 0.1) - zOffset) * tunnelDepth;
    float gate = smoothstep(0.4, 0.45, abs(fract(z) - 0.5));
    
    float lasers = sin(atan(uv.y, uv.x) * 8.0 + TIME * 4.0);
    lasers = pow(abs(lasers), 16.0) * laserPower;
    
    vec3 colA = primaryColor.rgb;
    vec3 colB = hsv2rgb(vec3(hueShift, 0.9, 1.0));
    vec3 col = mix(colA, colB, sin(z + TIME) * 0.5 + 0.5);
    
    vec3 finalColor = vec3(0.0);
    finalColor += col * (1.0 / (r + 0.2)) * gate * 0.4;
    finalColor += colB * lasers * (1.0 + beat * audioMed * 2.0);
    
    float centerGlow = smoothstep(0.5, 0.0, r);
    finalColor += colA * centerGlow * beat * audioBass;
    
    finalColor *= glowIntensity;
    
    float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalColor, alpha);
}
