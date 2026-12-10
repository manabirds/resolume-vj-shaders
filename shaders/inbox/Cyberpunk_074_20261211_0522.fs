/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.2 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.2, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (3.14159265 / 4.0);
    
    float a = atan(uv.y, uv.x) + t * rotationSpeed;
    float r = length(uv);
    
    // Keep center completely empty for safety
    if (r < 0.02) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    vec2 rotUV = vec2(cos(a), sin(a)) * r;
    
    float z = 1.0 / r + t * gateDensity;
    z = mod(z, gateDensity);
    
    float hexDist = abs(sdHexagon(rotUV, 0.5 + z * 0.1));
    float line = smoothstep(lineWidth, 0.0, hexDist);
    
    float audioPulse = 1.0 + audioHigh * 0.8 + audioBass * 0.5;
    float brightness = line * (1.0 / (z + 0.2)) * glowIntensity * audioPulse;
    
    vec3 col = hsv2rgb(vec3(hueShift + z * 0.1, 0.9, brightness));
    col += laserColor.rgb * brightness;
    
    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
