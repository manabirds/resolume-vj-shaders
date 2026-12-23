/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Cybernetic Circuit Core and Industrial Structures for Layer 4", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uComplexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.28318530718;
    vec2 tCircle = vec2(cos(t), sin(t));
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);

    vec2 p = uv * uComplexity + tCircle * 0.2;
    vec2 ip = floor(p);
    vec2 fp = fract(p);

    float randVal = hash(ip);
    float wireDist = abs(fp.x - 0.5) * step(0.5, randVal) + abs(fp.y - 0.5) * step(randVal, 0.5);
    float wire = smoothstep(0.08, 0.02, wireDist);

    float pulse = sin(t * 4.0 + randVal * 6.28) * 0.5 + 0.5;
    
    vec3 col = vec3(0.02, 0.03, 0.05);
    vec3 circuitColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), randVal);
    
    col += circuitColor * wire * (pulse + bass * 2.0) * uGlowIntensity;
    
    float centerFlash = 0.02 / (length(uv) + 1e-4) * bass;
    col += vec3(1.0, 1.0, 1.0) * centerFlash;

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
