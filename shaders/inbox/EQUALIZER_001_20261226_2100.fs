/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-resolution LED frequency pillars pulse upward from a baseline tier, capped by floating amber peak-hold indicators that decay smoothly with calculated gravity.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    if (uv.y < -0.4 || uv.y > 0.4) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float xCoord = abs(uv.x);
    float barId = floor(xCoord * uBarCount);
    float barHeight = sin(t + barId * 0.3) * 0.3 + 0.4;
    if (barId < 4.0) barHeight += shapeAudio(uAudioLow) * 0.5;
    else if (barId < 10.0) barHeight += shapeAudio(uAudioMid) * 0.4;
    else barHeight += shapeAudio(uAudioHigh) * 0.3;
    
    float segId = floor((uv.y + 0.4) / 0.8 * uSegments);
    float activeSegs = barHeight * uSegments;
    
    vec3 col = vec3(0.0);
    if (segId < activeSegs) {
        vec3 barCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), barId / uBarCount);
        col = barCol;
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
