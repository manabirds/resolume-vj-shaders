/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Bold chromatic RGB splits and high-energy neon data streams tear across the screen in dynamic horizontal slice displacements.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uGlitchIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSliceDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    p *= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    // Slice displacement based on Y coordinate and time
    float slice = floor(p.y * uSliceDensity + t * 5.0);
    float jitter = fract(sin(slice * 127.1 + tCircle.x * 13.0) * 43758.5453);
    
    float displacement = step(0.8, jitter) * uGlitchIntensity * (0.5 + bass);
    
    vec2 redUV = p + vec2(displacement * 0.05, 0.0);
    vec2 greenUV = p;
    vec2 blueUV = p - vec2(displacement * 0.05, 0.0);
    
    // Neon data stream pattern
    float streamR = sin(redUV.x * 10.0 + redUV.y * 20.0 + t * 10.0);
    float streamG = cos(greenUV.x * 12.0 - greenUV.y * 18.0 - t * 8.0);
    float streamB = sin(blueUV.x * 8.0 + t * 12.0);
    
    vec3 col = vec3(
        smoothstep(0.6, 0.9, abs(streamR)),
        smoothstep(0.6, 0.9, abs(streamG)),
        smoothstep(0.6, 0.9, abs(streamB))
    );
    
    col *= vec3(1.2, 0.2, 0.8) * (1.0 + high);
    col += vec3(0.0, 0.9, 1.0) * max(streamG, 0.0) * 0.5;
    
    gl_FragColor = vec4(col, 1.0);
}
