/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "frequency", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "rotation", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.5;
    
    float c = cos(rotation * t);
    float s = sin(rotation * t);
    mat2 rot = mat2(c, -s, s, c);
    vec2 p1 = rot * uv;
    
    float d1 = sin((p1.x + sin(t + p1.y * 2.0)) * frequency);
    float d2 = cos((p1.y - cos(t - p1.x * 2.0)) * frequency);
    
    float pattern = abs(d1 - d2);
    pattern = smoothstep(0.1, 0.9, pattern);
    
    float dist = length(uv);
    float centerMask = smoothstep(0.8, 0.1, dist);
    
    float intensity = pattern * centerMask * glowIntensity;
    
    vec3 col = hsv2rgb(vec3(fract(hueShift + dist * 0.2 + t * 0.1), 0.8, intensity));
    float alpha = dot(col, vec3(0.299, 0.587, 0.114));
    
    gl_FragColor = vec4(col, alpha);
}