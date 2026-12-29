/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A multi-layered mechanical iris shutter contracts and expands in rhythmic increments, exposing razor-sharp metallic blades around an immaculate pitch-black center safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.35, "MAX": 1.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapeAudio(audioBass);
    float openVal = max(uOpenAmount + bass * 0.3, 0.35);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float blades = floor(uBlades);
    float bladeAngle = mod(a + t, 6.2831853 / blades) - (3.14159265 / blades);
    float bladeDist = abs(bladeAngle) * r;
    float bladeEdge = smoothstep(0.015, 0.002, abs(bladeDist - openVal * 0.4));
    
    float ticks = sin(a * uTickDensity);
    float tickRing = smoothstep(0.9, 0.95, r) * smoothstep(0.96, 0.91, r) * step(0.6, abs(ticks));
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.6, 1.0) * bladeEdge * uGlow;
    col += vec3(0.8, 0.9, 1.0) * tickRing * uGlow;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
