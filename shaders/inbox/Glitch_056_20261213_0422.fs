/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 2.0, "Max": 50.0 }, { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centeredUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.5;
    
    float sliceY = floor(centeredUV.y * sliceDensity + sin(t + centeredUV.x * 10.0) * 2.0);
    float sliceOffset = step(0.85, fract(sin(sliceY * 43.7 + t * 2.0) * 43758.38));
    sliceOffset *= (sin(t * 10.0) * 0.5 + 0.5) * glitchIntensity;
    
    vec2 distortedUV = centeredUV;
    distortedUV.x += (sliceOffset * 0.1 * (fract(sin(sliceY) * 10.0) - 0.5));
    
    vec2 rUV = distortedUV + vec2(chromaSplit + beatPulse * 0.01, 0.0);
    vec2 gUV = distortedUV;
    vec2 bUV = distortedUV - vec2(chromaSplit + beatPulse * 0.01, 0.0);
    
    float streamR = step(0.95, fract(rUV.y * 5.0 + t * 3.0 + sin(rUV.x * 20.0)));
    float streamG = step(0.93, fract(gUV.y * 8.0 - t * 4.0 + cos(gUV.x * 15.0)));
    float streamB = step(0.90, fract(bUV.y * 6.0 + t * 5.0 + sin(bUV.x * 25.0)));
    
    vec3 col = vec3(0.0);
    col.r += streamR * primaryColor.r;
    col.g += streamG * primaryColor.g;
    col.b += streamB * primaryColor.b;
    
    float centerGlow = 0.02 / (length(distortedUV) + 0.05);
    col += vec3(centerGlow) * primaryColor.rgb * (1.0 + audioMed);
    
    col *= (1.0 - length(centeredUV) * 0.5);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
