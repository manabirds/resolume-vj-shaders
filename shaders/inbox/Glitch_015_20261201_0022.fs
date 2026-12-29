/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "waveFreq", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 }, { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "sliceCount", "TYPE": "float", "DEFAULT": 20.0, "MIN": 5.0, "MAX": 50.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = TIME * speed;
    
    float slice = floor(uv.y * sliceCount) / sliceCount;
    float sliceOffset = fract(sin(slice * 43.12 + t * 2.0) * 43758.5453);
    if (sliceOffset > 0.8) {
        uv.x += (sliceOffset - 0.8) * 0.2 * sin(t * 10.0);
    }
    
    vec2 uvR = uv + vec2(splitAmount, 0.0);
    vec2 uvB = uv - vec2(splitAmount, 0.0);
    
    float waveR = sin(uvR.y * waveFreq + t + cos(uvR.x * 3.0 + t) * 2.0);
    float waveG = sin(uv.y * waveFreq + t * 1.2 + sin(uv.x * 4.0 - t));
    float waveB = sin(uvB.y * waveFreq + t * 0.8 - cos(uvB.x * 2.0 + t));
    
    float dataStreamR = step(0.92, fract(uvR.x * 15.0 + t * 3.0 + waveR));
    float dataStreamG = step(0.92, fract(uv.x * 15.0 + t * 3.5 + waveG));
    float dataStreamB = step(0.92, fract(uvB.x * 15.0 + t * 4.0 + waveB));
    
    float patR = abs(uvR.y - 0.5 - 0.3 * waveR);
    float patG = abs(uv.y - 0.5 - 0.3 * waveG);
    float patB = abs(uvB.y - 0.5 - 0.3 * waveB);
    
    float lineR = smoothstep(0.08, 0.0, patR) + dataStreamR * 0.5;
    float lineG = smoothstep(0.08, 0.0, patG) + dataStreamG * 0.5;
    float lineB = smoothstep(0.08, 0.0, patB) + dataStreamB * 0.5;
    
    vec3 col = vec3(lineR, lineG, lineB);
    
    vec3 baseColor = hsv2rgb(vec3(fract(uv.x * 0.2 + hueShift + t * 0.05), 0.8, 0.9));
    col *= baseColor * glowIntensity;
    
    col = (1.0 - exp(-col * 1.3));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    
    gl_FragColor = vec4(col, luma);
}